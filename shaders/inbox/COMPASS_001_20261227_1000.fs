/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Inclined elliptical sighting rings tilt steadily around razor-thin cardinal compass needles in pitch-black space, firing pinpoint star glints whenever crossing orbital planes snap into alignment.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.0,
      "MAX": 2.5
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 2.0
    },
    {
      "NAME": "uTicks",
      "TYPE": "float",
      "DEFAULT": 72.0,
      "MIN": 24.0,
      "MAX": 144.0
    },
    {
      "NAME": "uTilt",
      "TYPE": "float",
      "DEFAULT": 0.45,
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
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
    }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv /= uScale;
    vec3 col = vec3(0.0);
    
    float t = mod(TIME * uSpeed, 8.0);
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    float ring1 = abs(r - 0.45);
    col += vec3(0.9, 0.7, 0.2) * smoothstep(0.008, 0.002, ring1) * (1.0 + audioMod);
    
    float ticks = abs(fract(a * uTicks / 6.2831853 + t * 0.1) - 0.5);
    if (r > 0.4 && r < 0.48) {
        col += vec3(1.0, 1.0, 1.0) * smoothstep(0.1, 0.0, ticks) * step(0.3, r);
    }
    
    float needle = abs(uv.x * cos(t) + uv.y * sin(t));
    col += vec3(0.0, 0.8, 1.0) * smoothstep(0.01, 0.0, needle) * smoothstep(0.6, 0.0, r);
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
