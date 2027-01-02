/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Linked great circles project from 4D space to form a glowing floating torus halo with a dark center.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.6 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.88, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float r = length(uv);
  
  if (r < uCenterGap) {
    gl_FragColor = vec4(0.0);
    return;
  }
  
  float t = TIME * uSpeed * 0.8;
  vec3 col = vec3(0.0);
  
  for (int i = 0; i < 6; i++) {
    float fi = float(i) * 1.047;
    vec2 rotUV = uv * mat2(cos(t + fi), -sin(t + fi), sin(t + fi), cos(t + fi));
    float d = abs(length(rotUV - vec2(sin(t * 0.5 + fi) * 0.2, 0.0)) - 0.35);
    float ring = smoothstep(0.03, 0.005, d);
    col += vec3(0.2, 0.7 + float(i)*0.05, 1.0) * ring;
  }
  
  col *= uGlow;
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
