/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Flashy Sci-Fi Mecha reactor core with rotating gears and glowing plasma rings.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 3.5,
      "MIN": 1.0,
      "MAX": 7.0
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
    float r = length(p);
    float a = atan(p.y, p.x);
    
    float audioB = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
    
    float core = sin(r * 10.0 - t * 4.0);
    float teeth = sin(a * 12.0 + t * 2.0);
    
    float ringMask = smoothstep(0.8, 0.85, r) * smoothstep(1.5, 1.4, r);
    float pattern = abs(core) * abs(teeth) * ringMask;
    
    vec3 col = vec3(0.0, 0.8, 1.0) * pattern * uGlow;
    col += vec3(1.0, 0.2, 0.5) * audioB * smoothstep(0.4, 0.2, r);
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
