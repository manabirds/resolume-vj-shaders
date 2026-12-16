/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "corePulse", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "metalReflect", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [0.1, 0.85, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopAngle = mod(TIME * speed, 8.0) * 0.785398163;
  vec2 tCirc = vec2(cos(loopAngle), sin(loopAngle));
  
  float beat = (audioBass > 0.001) ? audioBass : pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
  float r = length(uv);
  float phi = atan(uv.y, uv.x);
  
  float gear1 = abs(r - 0.38) - 0.025 + 0.015 * sin(phi * gearTeeth + loopAngle * 2.0);
  float gear2 = abs(r - 0.26) - 0.02 + 0.012 * sin(phi * (gearTeeth * 0.75) - loopAngle * 3.0);
  float teeth = min(smoothstep(0.012, 0.002, gear1), smoothstep(0.012, 0.002, gear2));
  
  vec3 lightDir = normalize(vec3(tCirc.x, tCirc.y, 0.8));
  vec2 norm2D = normalize(uv + vec2(0.0001));
  float specular = pow(max(dot(vec3(norm2D, 0.5), lightDir), 0.0), 16.0) * metalReflect;
  
  float reticle = smoothstep(0.008, 0.002, abs(uv.x) * step(abs(uv.y), 0.45)) + smoothstep(0.008, 0.002, abs(uv.y) * step(abs(uv.x), 0.45));
  float sweep = pow(max(0.0, cos(phi - loopAngle * 2.0)), 12.0) * smoothstep(0.48, 0.1, r);
  float core = (0.015 / (r + 0.03)) * (1.0 + beat * corePulse * 1.5);
  float rings = smoothstep(0.015, 0.003, abs(r - 0.12)) + smoothstep(0.012, 0.002, abs(r - 0.46));
  
  vec3 baseCol = hsv2rgb(vec3(fract(hueShift + 0.55), 0.85, 1.0)) * coreColor.rgb;
  vec3 coreCol = mix(baseCol, vec3(1.0, 0.95, 0.85), clamp(core * 0.4, 0.0, 1.0));
  
  vec3 col = vec3(0.0);
  col += vec3(0.4, 0.5, 0.6) * teeth * (0.6 + specular * 1.2);
  col += baseCol * rings * 1.1;
  col += coreCol * core * glowIntensity;
  col += baseCol * (sweep * 1.4 + reticle * 0.8);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
