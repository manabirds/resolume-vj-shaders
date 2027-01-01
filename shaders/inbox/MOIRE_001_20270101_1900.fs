/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "An intense moiré interference matrix of spinning fine-line circular rings and rotating diagonal grids creates shimmering moiré blooming across a stark black canvas.",
  "INPUTS": [
    {"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0},
    {"NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0},
    {"NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0},
    {"NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true}
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float kick = pow(clamp(uAudioFFT, 0.0, 1.0), 2.5);
  
  float r = length(uv);
  float ang = atan(uv.y, uv.x);
  
  float c1 = sin((r - t * 0.2) * uDensity * 3.14159265);
  
  float cosA = cos(t * 0.1), sinA = sin(t * 0.1);
  mat2 rot = mat2(cosA, -sinA, sinA, cosA);
  vec2 rotUV = rot * uv;
  float c2 = sin((rotUV.x + uOffset) * uDensity * 3.14159265) * cos((rotUV.y - uOffset) * uDensity * 3.14159265);
  
  float moire = abs(c1 * c2);
  moire = pow(moire, uSharpness) * (1.0 + kick * 2.0);
  
  vec3 col = vec3(0.0, 0.9, 1.0) * moire;
  col += vec3(0.9, 0.1, 0.8) * moire * 0.5;
  
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  col *= luma;
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
