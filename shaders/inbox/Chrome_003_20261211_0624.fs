/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "warpScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "metallicRoughness", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "chromeTint", "TYPE": "color", "DEFAULT": [0.85, 0.9, 1.0, 1.0] }
  ]
}*/
float fluidHeight(vec2 p, float loopT) {
  vec2 shift = vec2(cos(loopT), sin(loopT));
  vec2 q = p + shift * 0.3;
  float h1 = sin(q.x * 2.0 + sin(q.y * 1.5) + loopT);
  float h2 = cos(q.y * 2.5 + sin(q.x * 2.0) - loopT);
  float h3 = sin((q.x + q.y) * 2.2 + loopT * 1.5);
  return (h1 + h2 + h3) * 0.333;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float loopT = loopProgress * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.25 + audioBass * 0.25;

  vec2 p = uv * warpScale;
  float h = fluidHeight(p, loopT);
  
  // Analytical 2.5D Gradient Surface Normal
  vec2 eps = vec2(0.01, 0.0);
  float hX = fluidHeight(p + eps.xy, loopT) - fluidHeight(p - eps.xy, loopT);
  float hY = fluidHeight(p + eps.yx, loopT) - fluidHeight(p - eps.yx, loopT);
  vec3 norm = normalize(vec3(-hX, -hY, metallicRoughness * 0.15));

  // Spherical Studio Reflection
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 refl = reflect(-viewDir, norm);
  float fresnel = pow(1.0 - max(dot(norm, viewDir), 0.0), 3.0);

  // Thin-film Iridescent Sheen
  vec3 rainbow = 0.5 + 0.5 * cos(refl.z * 12.0 + vec3(0.0, 2.0, 4.0) + loopT);
  vec3 chrome = mix(chromeTint.rgb * (refl.y * 0.4 + 0.6), rainbow, iridescence * 0.65);
  
  // Specular Light Points
  vec3 lightDir = normalize(vec3(cos(loopT), sin(loopT), 0.8));
  float spec = pow(max(dot(refl, lightDir), 0.0), 24.0);

  vec3 col = chrome + vec3(1.0) * spec * (1.2 + beat) + rainbow * fresnel * 0.6;
  col = col / (1.0 + col * 0.4);

  gl_FragColor = vec4(col, 1.0);
}
