/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "density",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 1.0,
      "MAX": 20.0
    },
    {
      "NAME": "splitAmount",
      "TYPE": "float",
      "DEFAULT": 0.015,
      "MIN": 0.0,
      "MAX": 0.05
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.1,
      "MAX": 1.5
    },
    {
      "NAME": "primaryColor",
      "TYPE": "color",
      "DEFAULT": [0.0, 0.9, 1.0, 1.0]
    }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 p = (gl_FragCoord.xy * 2.0 - RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  float t = TIME * speed + phase * 6.2831853;
  float audioBoost = 1.0 + audioBass * 0.8 + audioVolume * 0.5;
  
  // Horizontal slice displacement
  float slice = step(0.92, fract(p.y * density + t * 2.0));
  p.x += (slice - 0.5) * 0.1 * audioBoost;
  
  // Cyber data streams
  float stream = step(0.7, fract(sin(p.x * 15.0 + t) * 43758.5453));
  float wave = sin(p.x * density + t) * cos(p.y * density - t);
  float pattern = abs(wave) * stream;
  
  // Chromatic split
  vec3 col = vec3(0.0);
  for (int i = 0; i < 3; i++) {
    float offset = (float(i) - 1.0) * splitAmount * audioBoost;
    vec2 uvSplit = p + vec2(offset, 0.0);
    float w = abs(sin(uvSplit.x * density + t) * cos(uvSplit.y * density - t));
    float lineBeam = smoothstep(0.7, 0.9, w) * (1.0 - abs(uvSplit.y));
    
    if (i == 0) col.r += lineBeam;
    if (i == 1) col.g += lineBeam;
    if (i == 2) col.b += lineBeam;
  }
  
  vec3 baseTint = hsv2rgb(vec3(hueShift + t * 0.05, 0.8, 1.0)) * primaryColor.rgb;
  col *= baseTint * glowIntensity * audioBoost;
  
  // Add sharp high-contrast core
  float core = smoothstep(0.8, 0.98, pattern) * (audioBass + 0.5);
  col += vec3(core) * primaryColor.rgb * glowIntensity;
  
  // Pure black background framing
  col = clamp(col, 0.0, 1.0);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  
  gl_FragColor = vec4(col, alpha);
}