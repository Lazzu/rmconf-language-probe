# The Ruby half of the fixture's language coverage.
#
# Ruby has symbols, calls, inherits (including mixes), and imports. It has no
# route recogniser and only a URI-literal data-store detector.

require "json"

# A stop on a delivery route.
class Stop
  attr_reader :name

  # A stop is named after the place it serves.
  def initialize(name)
    @name = name
  end

  # The stop as it appears on the driver's sheet.
  def describe
    format_stop(@name)
  end

  private

  def format_stop(name)
    "stop: #{name}"
  end
end

# A stop that is also a pickup point.
class PickupStop < Stop
  include Comparable

  # A pickup stop sorts by the name it was given.
  def <=>(other)
    name <=> other.name
  end

  # A pickup stop describes itself differently from a plain stop.
  def describe
    "pickup at #{name}"
  end
end

# A driver's sheet, which asks every stop to describe itself.
class DriverSheet
  attr_reader :stop

  # A sheet is written for one stop.
  def initialize(stop)
    @stop = stop
  end

  # The line a driver reads.
  def line
    @stop.describe
  end
end
