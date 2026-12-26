/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Brutalist metallic industrial structures feature brushed-metal specular reflections and neon rim lighting framing an intense visual core.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "uRoughness", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  // Heavy industrial gate frame SDF simulation
  vec2 q = abs(uv) - vec2(0.8, 0.6);
  float d = max(q.x, q.y);
  float gate = smoothstep(0.05, 0.0, abs(d - 0.1) - 0.02);
  
  // Piston piston motion
  float piston = sin(t * 4.0) * 0.2;
  float core = smoothstep(0.3, 0.0, length(uv + vec2(0.0, piston)) - 0.15);
  
  vec3 metalCol = vec3(0.15, 0.18, 0.22) + vec3(0.05) * sin(uv.x * 20.0);
  vec3 neonCol = vec3(1.0, 0.1, 0.3) * (1.0 + pow(clamp(uAudioBass, 0.0, 1.0), 2.5) * 2.0);
  
  vec3 col = metalCol * (1.0 - gate * 0.5) + neonCol * (gate + core);
  gl_FragColor = vec4(col, 1.0);
}
