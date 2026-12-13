/*{
  "ISFVSN": "2.0",
  "CATEGORIES": [
    "Mecha"
  ],
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "gearScale",
      "TYPE": "float",
      "DEFAULT": 8.0,
      "MIN": 3.0,
      "MAX": 16.0
    },
    {
      "NAME": "coreSize",
      "TYPE": "float",
      "DEFAULT": 0.3,
      "MIN": 0.1,
      "MAX": 0.8
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 1.5
    },
    {
      "NAME": "laserSpin",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": -2.0,
      "MAX": 2.0
    },
    {
      "NAME": "accentColor",
      "TYPE": "color",
      "DEFAULT": [1.0, 0.2, 0.1, 1.0]
    }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    vec3 col = vec3(0.0);
    
    // Core plasma ring
    float coreDist = abs(r - coreSize);
    float coreGlow = 0.01 / (coreDist + 0.01);
    float corePulse = 0.5 + 0.5 * sin(t * 4.0 + audioBass * 3.0);
    col += accentColor.rgb * coreGlow * (0.5 + 0.5 * corePulse);
    
    // Rotating mechanical gears / teeth
    float gearAngle = a + t * laserSpin;
    float teeth = sin(gearAngle * gearScale);
    float gearRing = smoothstep(0.4, 0.42, r) - smoothstep(0.55, 0.57, r);
    float gearPattern = gearRing * clamp(teeth * 2.0 + 0.5, 0.0, 1.0);
    
    vec3 gearCol = mix(vec3(0.2, 0.6, 1.0), accentColor.rgb, sin(t + r * 5.0) * 0.5 + 0.5);
    col += gearCol * gearPattern * 1.5;
    
    // Reticle crosshairs & laser locks
    float cross = min(abs(uv.x), abs(uv.y));
    float crossMask = smoothstep(0.003, 0.0, cross) * step(0.2, r) * step(r, 0.7);
    col += vec3(0.8, 1.0, 0.9) * crossMask * (0.8 + 0.4 * tCircle.x);
    
    // Outer energy pulse ring
    float pulseRing = smoothstep(0.02, 0.0, abs(r - (0.6 + 0.05 * tCircle.y)));
    col += accentColor.rgb * pulseRing * 2.0;
    
    col *= glowIntensity * (1.0 + audioMed * 0.5);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
