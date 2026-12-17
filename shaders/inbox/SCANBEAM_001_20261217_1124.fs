/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

vec3 acesTonemap(vec3 x) {
  float a = 2.51; float b = 0.03; float c = 2.43; float d = 0.59; float e = 0.14;
  return clamp((x*(a*x+b))/(x*(c*x+d)+e), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = fract(TIME * uSpeed / 8.0) * 6.2831853;
  float bass = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);

  vec3 accumColor = vec3(0.0);
  float count = floor(uBeamCount);

  for(float i = 0.0; i < 16.0; i++) {
    if (i >= count) break;
    float angle = tLoop + i * (6.2831853 / count) + sin(tLoop * 2.0 + i) * uSpread;
    vec2 dir = vec2(cos(angle), sin(angle));
    vec2 normal = vec2(-dir.y, dir.x);

    float dist = abs(dot(uv, normal));
    float along = dot(uv, dir);
    float attenuation = exp(-abs(along) * 1.5);

    float core = exp(-dist * uSharpness * 6.0);
    float halo = exp(-dist * uSharpness * 1.2) * 0.4;
    float beamVal = (core * 2.5 + halo) * attenuation;

    float hue = fract(0.55 + hueShift + i * 0.12);
    vec3 beamCol = hsv2rgb(vec3(hue, 0.85, 1.0)) * beamVal;
    accumColor += beamCol;
  }

  accumColor *= (1.0 + bass * 0.8);
  vec3 finalCol = acesTonemap(accumColor);
  float luma = max(finalCol.r, max(finalCol.g, finalCol.b));
  finalCol *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(finalCol.r, max(finalCol.g, finalCol.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(finalCol, alpha);
}
