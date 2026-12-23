/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Heavy architectural Techno & Industrial structural overlay with 2.5D SDF normal lighting.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.0
    },
    {
      "NAME": "uAudioBass",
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
    float audioB = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
    
    vec2 gp = abs(p) - 0.8;
    float d = max(gp.x, gp.y);
    
    float gate = abs(sin(p.x * 3.0 + t) * cos(p.y * 3.0 - t));
    float lines = smoothstep(0.05, 0.1, gate);
    
    vec3 col = vec3(0.0);
    if (abs(uv.x) > 0.3 || abs(uv.y) > 0.3) {
        col = vec3(0.1, 0.8, 1.0) * (1.0 - lines) * uGlow;
        col += vec3(1.0, 0.1, 0.3) * audioB * step(0.8, lines);
    } else {
        col = vec3(0.0);
    }
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
