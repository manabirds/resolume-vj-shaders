/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "A symmetric LED spectrum equalizer features glowing frequency bars and falling peak-hold markers arranged around a secure center void. [Layer3 / Blend: Add or Screen]",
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
    vec2 p = vec2(abs(uv.x), uv.y);
    
    float t = TIME * uSpeed;
    float bLow = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float bMid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float bHigh = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    float barId = floor(p.x * uBarCount);
    float barNorm = barId / uBarCount;
    
    float audioVal = mix(bLow, bMid, barNorm);
    audioVal = mix(audioVal, bHigh, smoothstep(0.6, 1.0, barNorm));
    
    float barHeight = 0.2 + 0.5 * sin(t + barId * 0.5) * 0.2 + audioVal * 0.8;
    
    float cellId = floor(p.y * uSegments);
    float cellNorm = cellId / uSegments;
    
    float active = step(cellNorm, barHeight) * step(0.15, p.x);
    float peak = step(abs(cellNorm - barHeight), 0.03);
    
    vec3 col = vec3(0.0, 0.8, 1.0) * active;
    col += vec3(1.0, 0.1, 0.8) * peak;
    col += vec3(1.0, 1.0, 1.0) * active * peak;
    
    col *= smoothstep(1.15, 0.75, abs(uv.x));
    col = col / (1.0 + col);
    col *= smoothstep(0.02, 0.08, length(col));
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
