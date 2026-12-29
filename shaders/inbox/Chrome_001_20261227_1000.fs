/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Viscous liquid chrome undulates across the entire frame with mirror-bright spherical reflections and thin-film iridescent highlights along swelling mercury crests.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 2.5
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 0.5,
      "MAX": 4.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float t = TIME * speed;

  float h = sin(uv.x * 3.0 + t) * cos(uv.y * 3.0 - t);
  vec2 grad = vec2(cos(uv.x * 3.0 + t) * cos(uv.y * 3.0 - t), -sin(uv.x * 3.0 + t) * sin(uv.y * 3.0 - t));
  vec3 normal = normalize(vec3(-grad, 1.0));

  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 refl = reflect(-viewDir, normal);
  float fresnel = pow(1.0 - max(dot(normal, viewDir), 0.0), 3.0);

  vec3 col = vec3(0.5) + 0.5 * refl;
  col += vec3(0.2, 0.6, 0.9) * fresnel * uGlow;

  col = (1.0 - exp(-col * 1.3));
  gl_FragColor = vec4(col, 1.0);
}
