/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "zoom", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 4.0 },
    { "NAME": "swirlPower", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "saturation", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.2 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "contrast", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.8, "MAX": 2.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBass;
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  // Vortex spiral coordinate distortion
  float angleMod = a + sin(r * swirlPower - t) * 1.5 + (0.3 * beat);
  vec2 p = vec2(cos(angleMod), sin(angleMod)) * r * zoom;
  
  // Multiscale sine plasma warps
  float v1 = sin(p.x * 3.0 + t) + cos(p.y * 3.5 - t);
  float v2 = sin(p.y * 4.0 + v1 + t * 1.5);
  float v3 = sin(length(p + vec2(v1, v2)) * 5.0 - t * 2.0);
  
  float pattern = (v1 + v2 + v3) * 0.3333;
  
  vec3 col1 = hsv2rgb(vec3(fract(hueShift + 0.1), saturation, 1.0));
  vec3 col2 = hsv2rgb(vec3(fract(hueShift + 0.45), saturation * 0.9, 0.9));
  vec3 col3 = hsv2rgb(vec3(fract(hueShift + 0.8), saturation, 1.0));
  
  vec3 col = mix(col1, col2, smoothstep(-0.6, 0.2, pattern));
  col = mix(col, col3, smoothstep(0.1, 0.8, pattern));
  
  // Center vignette and contrast enhancement
  col = pow(col, vec3(contrast));
  col *= (0.6 + 0.4 * smoothstep(1.5, 0.2, r));
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
