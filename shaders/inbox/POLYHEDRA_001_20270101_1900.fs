/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "A luminous golden icosahedron and an inner counter-spinning silver octahedron lock into geometric resonance, tracing sharp vector lines through empty space.",
  "INPUTS": [
    {"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0},
    {"NAME": "uScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0},
    {"NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.0},
    {"NAME": "uRotSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": -2.0, "MAX": 2.0},
    {"NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.05},
    {"NAME": "uVertexFlare", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0},
    {"NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true}
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  float r = length(uv);
  float ang = atan(uv.y, uv.x) + t * uRotSpeed;
  
  float poly1 = abs(sin(ang * 5.0)) * 0.2 + 0.4;
  float edge1 = smoothstep(uLineWidth + kick * 0.01, 0.0, abs(r - poly1));
  
  float poly2 = abs(cos(ang * 4.0 - t * 2.0)) * 0.15 + 0.2;
  float edge2 = smoothstep(uLineWidth, 0.0, abs(r - poly2));
  
  vec3 col = vec3(1.0, 0.8, 0.2) * edge1 * uGglow * (1.0 + kick);
  col += vec3(0.2, 0.8, 1.0) * edge2 * uGlow;
  
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  col *= luma;
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
