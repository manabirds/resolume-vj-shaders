/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric LED spectrum equalizer with peak hold and audio reactivity.",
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
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    vec3 col = vec3(0.0);
    float ax = abs(uv.x);
    
    float edgeFade = smoothstep(1.15, 0.75, ax);
    
    if (ax < 0.6 && abs(uv.y) < 0.6) {
        float id = floor(ax * uBarCount);
        float centerFactor = 1.0 - (id / uBarCount);
        
        float audioVal = mix(pow(clamp(uAudioLow, 0.0, 1.0), 2.5), pow(clamp(uAudioMid, 0.0, 1.0), 2.5), id / uBarCount);
        audioVal = mix(audioVal, pow(clamp(uAudioHigh, 0.0, 1.0), 2.5), step(0.7, id / uBarCount));
        
        float wave = sin(t * 2.0 + id * 0.5) * 0.25 + 0.5;
        float height = clamp(wave * 0.4 + audioVal * 0.8 + 0.1, 0.05, 0.95);
        
        float segY = (uv.y + 0.5);
        float segIndex = floor(segY * uSegments);
        float segFraction = fract(segY * uSegments);
        
        float active = step(segIndex / uSegments, height);
        float cellMask = step(0.12, segFraction) * step(segFraction, 0.88);
        
        if (active > 0.0 && cellMask > 0.0) {
            float topCell = step(height - (1.0 / uSegments), segIndex / uSegments);
            vec3 barCol = mix(vec3(0.0, 0.6, 1.0), vec3(0.0, 1.0, 0.8), segIndex / uSegments);
            barCol = mix(barCol, vec3(1.0, 1.0, 1.0), topCell * 0.8);
            barCol = mix(barCol, vec3(1.0, 0.0, 0.8), topCell * step(0.85, segIndex / uSegments));
            col = barCol * edgeFade;
        }
    }
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
