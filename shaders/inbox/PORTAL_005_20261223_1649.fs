/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Infinite-mirror polygonal neon portal with twist rotation and depth recursion.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uSides",
      "TYPE": "float",
      "DEFAULT": 8.0,
      "MIN": 4.0,
      "MAX": 10.0
    },
    {
      "NAME": "uTwist",
      "TYPE": "float",
      "DEFAULT": 0.35,
      "MIN": -1.5,
      "MAX": 1.5
    },
    {
      "NAME": "uFrameWidth",
      "TYPE": "float",
      "DEFAULT": 0.015,
      "MIN": 0.005,
      "MAX": 0.04
    },
    {
      "NAME": "uAudioLow",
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
    float audioL = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    for (int i = 0; i < 10; i++) {
        float fi = float(i);
        float scale = exp(-fract(fi / 10.0 - t * 0.2) * 2.0);
        
        float ang = fi * uTwist + t;
        mat2 rot = mat2(cos(ang), -sin(ang), sin(ang), cos(ang));
        vec2 p = rot * uv * scale;
        
        float d = max(abs(p.x), abs(p.y));
        float ring = smoothstep(0.4 - uFrameWidth, 0.4, d) - smoothstep(0.4, 0.4 + uFrameWidth, d);
        
        vec3 frameCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.7, 0.2, 1.0), fi / 10.0);
        col += frameCol * ring * (1.0 + audioL * 2.0);
    }
    
    col = col / (col + vec3(1.0));
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
