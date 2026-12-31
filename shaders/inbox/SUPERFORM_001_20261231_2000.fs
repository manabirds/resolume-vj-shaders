/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A luminous symmetrical Gielis superformula geometric emblem morphs its petals smoothly across concentric contour rings on a pure black field.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 2.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uLobes",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 3.0,
      "MAX": 12.0
    },
    {
      "NAME": "uMorph",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.0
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
  
  float audioBoost = pow(clamp(audioBass + uAudioLow, 0.0, 1.0), 2.5);
  
  vec2 p = uv / uScale;
  float r = length(p);
  float theta = atan(p.y, p.x);
  
  float m = uLobes;
  float shape = pow(abs(cos(m * theta * 0.25)), 2.0) + pow(abs(sin(m * theta * 0.25)), 2.0);
  float radius = pow(shape, -0.25 + uMorph * 0.2);
  
  float d = abs(r - radius * 0.45);
  float ring = smoothstep(0.015, 0.0, d) * uGlow;
  
  vec3 col = vec3(0.0);
  col += vec3(0.0, 0.8, 1.0) * ring * (1.0 + audioBoost * 1.5);
  col += vec3(0.6, 0.1, 0.9) * smoothstep(0.04, 0.0, abs(r - 0.3)) * 0.5;
  
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
