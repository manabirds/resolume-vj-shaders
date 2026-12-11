/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "liquidViscosity", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 5.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "fresnelRim", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "reflectionGrip", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 1.8 },
    { "NAME": "colorTint", "TYPE": "color", "DEFAULT": [0.85, 0.9, 1.0, 1.0] }
  ]
}*/
// Fast analytical domain-warped FBM height function
float mercuryHeight(vec2 p, vec2 tCircle, float beat) {
  float h = 0.0;
  vec2 q = vec2(
    sin(p.x * 2.1 + tCircle.x) + cos(p.y * 1.7 + tCircle.y),
    cos(p.x * 1.8 - tCircle.y) + sin(p.y * 2.3 + tCircle.x)
  );
  vec2 warp = p + q * 0.45;
  h += sin(warp.x * 3.0 + tCircle.x * 1.2) * cos(warp.y * 3.0 + tCircle.y * 1.2);
  h += 0.5 * sin(warp.x * 6.0 - tCircle.y * 2.0) * cos(warp.y * 6.0 + beat);
  return h * 0.5;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float theta = tLoop * 6.2831853;
  vec2 tCircle = vec2(cos(theta), sin(theta));
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + audioBass * 0.7);

  vec2 p = uv * liquidViscosity;
  
  // Calculate 2.5D surface normal via finite difference of height field
  vec2 eps = vec2(0.008, 0.0);
  float hCenter = mercuryHeight(p, tCircle, beat);
  float hX = mercuryHeight(p + eps.xy, tCircle, beat);
  float hY = mercuryHeight(p + eps.yx, tCircle, beat);
  vec3 norm = normalize(vec3(-(hX - hCenter) / eps.x, -(hY - hCenter) / eps.x, 1.0));

  // Spherical environment reflection vector
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 refl = reflect(-viewDir, norm);

  // High-contrast studio HDR reflection environment mapping
  float envStripe1 = pow(max(sin(refl.x * 8.0 + refl.y * 5.0), 0.0), 12.0) * 1.4;
  float envStripe2 = pow(max(cos(refl.y * 12.0 - refl.z * 6.0), 0.0), 16.0) * 1.8;
  float studioLight = (envStripe1 + envStripe2) * reflectionGrip;

  // Fresnel Rim
  float fresnel = pow(1.0 - max(dot(norm, viewDir), 0.0), 2.5) * fresnelRim;

  // Thin-film Iridescent rainbow sheen on glancing angles
  vec3 rainbow = 0.5 + 0.5 * cos(6.2831853 * (vec3(0.0, 0.33, 0.67) + fresnel * 1.2 + tLoop));

  // Liquid chrome base metal
  vec3 baseChrome = colorTint.rgb * (0.15 + 0.85 * studioLight);
  vec3 col = baseChrome + rainbow * (fresnel * iridescence);
  col += vec3(fresnel * 0.7); // Bright metallic crests

  gl_FragColor = vec4(col, 1.0);
}
