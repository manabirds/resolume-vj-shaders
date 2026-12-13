/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "waveComplexity", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "iridescenceGain", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "chromeReflect", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

// Fast analytical fluid height map
float fluidHeight(vec2 p, vec2 tC) {
  float h = 0.0;
  h += sin(p.x * 2.0 + tC.x * 2.0) * cos(p.y * 2.0 + tC.y * 2.0) * 0.5;
  h += sin(p.x * 4.0 - tC.y * 3.0 + p.y * 3.0) * 0.25;
  h += cos(length(p) * 6.0 - tC.x * 4.0) * 0.2;
  return h;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed * 0.125) * 6.2831853;
  vec2 tCircle = vec2(cos(t), sin(t));
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.3 + audioBass * 0.2;

  vec2 p = uv * waveComplexity;
  float h = fluidHeight(p, tCircle) * (1.0 + beat * 0.3);

  // Analytical 2.5D Surface Normal from gradients
  vec2 grad = vec2(dFdx(h), dFdy(h));
  vec3 N = normalize(vec3(-grad * 12.0, 0.35));
  vec3 V = vec3(0.0, 0.0, 1.0);

  // Fresnel Rim
  float fresnel = pow(1.0 - max(dot(N, V), 0.0), 3.0);

  // Spherical Environment Reflection Vector
  vec3 R = reflect(-V, N);
  
  // Thin-film iridescent rainbow sheen
  vec3 irid = hsv2rgb(vec3(fract(R.x * 0.7 + R.y * 0.7 + hueShift), 0.85, 1.0));
  
  // Liquid chrome metallic shading
  float spec = pow(max(dot(R, normalize(vec3(tCircle, 0.8))), 0.0), 40.0) * chromeReflect;
  vec3 col = mix(vec3(0.12, 0.14, 0.18), vec3(0.95), fresnel * 0.9);
  col += irid * fresnel * iridescenceGain;
  col += vec3(spec * 1.5);

  // Vignette
  col *= smoothstep(1.3, 0.4, length(uv));
  col = col / (1.0 + col * 0.35);

  gl_FragColor = vec4(col, 1.0);
}
