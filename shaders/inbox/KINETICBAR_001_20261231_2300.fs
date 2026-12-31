/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "An articulated array of stage lighting bars tilts and sweeps in coordinated mechanical waves.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.1,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uBarCount",
      "TYPE": "float",
      "DEFAULT": 8.0,
      "MIN": 4.0,
      "MAX": 12.0
    },
    {
      "NAME": "uSpread",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.3,
      "MAX": 1.4
    },
    {
      "NAME": "uStrobe",
      "TYPE": "float",
      "DEFAULT": 0.5,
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
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float high = pow(clamp(audioHigh + uAudioHigh, 0.0, 1.0), 2.5);
    
    vec2 p = vec2(abs(uv.x), uv.y);
    
    float bars = 0.0;
    for (int i = 0; i < 12; i++) {
        if (float(i) >= uBarCount) break;
        float fi = float(i);
        float yPos = (fi / uBarCount - 0.5) * uSpread;
        float tilt = sin(t + fi * 0.5) * 0.1;
        float d = abs(p.y - yPos - tilt);
        bars += smoothstep(0.02, 0.0, d) * smoothstep(0.6, 0.0, p.x);
    }
    
    vec3 col = vec3(0.0);
    col += vec3(1.0, 0.9, 0.8) * bars;
    col += vec3(0.1, 0.8, 1.0) * bars * (1.0 + high);
    
    col = col / (1.0 + col);
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    col *= smoothstep(0.02, 0.08, lum);
    
    gl_FragColor = vec4(col, alpha);
}
