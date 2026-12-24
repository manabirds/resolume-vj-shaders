/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Razor-sharp topographic elevation contour lines with pseudo-3D perspective tilt.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uLevels",
      "TYPE": "float",
      "DEFAULT": 16.0,
      "MIN": 4.0,
      "MAX": 40.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.2,
      "MIN": 0.5,
      "MAX": 6.0
    },
    {
      "NAME": "uTilt",
      "TYPE": "float",
      "DEFAULT": 0.35,
      "MIN": 0.0,
      "MAX": 0.8
    },
    {
      "NAME": "uAudioMid",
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
    
    vec2 p = uv * uScale;
    p.y += uv.y * uTilt;
    
    vec2 timeOffset = vec2(cos(t), sin(t)) * 0.5;
    vec2 q = p + timeOffset;
    
    float h = sin(q.x) * cos(q.y) + sin(q.x * 0.5) * cos(q.y * 0.5);
    
    float audioM = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float contour = abs(fract(h * uLevels + t) - 0.5) / max(fwidth(h * uLevels), 0.0001);
    float lineMask = smoothstep(0.1, 0.0, contour);
    
    vec3 col = mix(vec3(0.0, 0.6, 1.0), vec3(1.0, 0.8, 0.0), h * 0.5 + 0.5);
    col *= lineMask * (1.0 + audioM * 2.5);
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
