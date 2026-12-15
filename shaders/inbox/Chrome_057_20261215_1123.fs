/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "flowScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "fluidViscosity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "specularBoost", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "tintColor", "TYPE": "color", "DEFAULT": [0.85, 0.9, 1.0, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": -1.0, "MAX": 1.0 }
  ]
}*/
// Fast analytical Domain Warped Height
float fluidHeight(vec2 p, float timeAng) {
  vec2 motion = vec2(cos(timeAng), sin(timeAng));
  vec2 q = vec2(
    sin(p.x + motion.x + sin(p.y * 1.5)),
    cos(p.y + motion.y + cos(p.x * 1.5))
  );
  vec2 r = vec2(
    sin(q.x * 2.0 + motion.y * 0.7),
    cos(q.y * 2.0 + motion.x * 0.7)
  );
  return sin((p.x + r.x) * 1.5) * cos((p.y + r.y) * 1.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float timeAng = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float bassKick = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBass;

  vec2 p = uv * flowScale;
  float eps = 0.015 * fluidViscosity;
  
  // Surface normal from height gradient
  float hCenter = fluidHeight(p, timeAng);
  float hX = fluidHeight(p + vec2(eps, 0.0), timeAng);
  float hY = fluidHeight(p + vec2(0.0, eps), timeAng);
  
  vec3 n = normalize(vec3((hCenter - hX) / eps, (hCenter - hY) / eps, 0.85 + bassKick * 0.2));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 refVec = reflect(-viewDir, n);

  // 3D Metallic Specular Highlight
  vec3 lightDir = normalize(vec3(cos(timeAng * 0.6), sin(timeAng * 0.6), 0.8));
  float spec = pow(max(dot(refVec, lightDir), 0.0), 36.0) * specularBoost;
  
  // Fresnel Rim Sheen
  float fresnel = pow(1.0 - max(dot(n, viewDir), 0.0), 3.0);

  // Thin-film Iridescent Rainbow
  float iridAngle = dot(refVec, vec3(0.577)) * 3.14159 + hueShift * 6.2831853;
  vec3 rainbow = 0.5 + 0.5 * cos(iridAngle + vec3(0.0, 2.0, 4.0));
  
  // Chrome Liquid Base + Highlights
  vec3 chrome = vec3(0.2) + fresnel * 0.7 + spec * 1.2;
  chrome = mix(chrome * tintColor.rgb, rainbow, fresnel * iridescence);

  // Soft vignette so background never overpowers foreground logos
  chrome *= smoothstep(1.3, 0.35, length(uv));
  gl_FragColor = vec4(clamp(chrome, 0.0, 1.0), 1.0);
}
