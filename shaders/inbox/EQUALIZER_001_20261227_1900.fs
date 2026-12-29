/*{
  "ISFVSN": "2.0",
  "CATEGORIES": ["EQUALIZER"],
  "DESCRIPTION": "Mirrored columns of segmented LED spectrum bars surge cleanly upward against wide black negative space while floating peak-hold caps drift smoothly down. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uBarCount",
      "TYPE": "float",
      "DEFAULT": 18.0,
      "MIN": 8.0,
      "MAX": 32.0
    },
    {
      "NAME": "uSegments",
      "TYPE": "float",
      "DEFAULT": 20.0,
      "MIN": 8.0,
      "MAX": 40.0
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioMid",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioHigh",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  // Bottom-aligned layout
  uv.y += 0.45;
  
  float ax = abs(uv.x);
  vec3 col = vec3(0.0);
  
  if (ax < 0.8 && uv.y > 0.0 && uv.y < 0.9) {
    float barId = floor(ax / (0.8 / uBarCount));
    float normX = barId / uBarCount;
    
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioEnv = mix(pow(clamp(uAudioLow, 0.0, 1.0), 2.5), pow(clamp(uAudioHigh, 0.0, 1.0), 2.5), normX);
    float barHeight = 0.2 + 0.5 * sin(t + barId * 0.4) + 0.6 * audioEnv;
    
    float segId = floor(uv.y * uSegments);
    float maxSegs = floor(barHeight * uSegments);
    
    if (segId < maxSegs) {
      float cell = fract(uv.y * uSegments);
      if (cell > 0.15) {
        vec3 barColor = mix(vec3(0.0, 0.8, 1.0), vec3(0.2, 0.3, 1.0), normX);
        if (segId >= maxSegs - 1.0) {
          barColor = vec3(1.0, 0.2, 0.7); // Peak cap
        }
        col = barColor * 1.5;
      }
    }
  }

  float edgeFade = smoothstep(0.85, 0.65, abs(uv.x));
  col *= edgeFade;

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  col *= luma;

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
