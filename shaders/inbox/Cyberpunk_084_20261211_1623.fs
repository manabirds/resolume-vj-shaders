/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "tunnelTwist", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "laserBloom", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserSpread", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.08, 0.65, 1.0] }
  ]
}*/
float hexDist(vec2 p) {
  p = abs(p);
  return max(dot(p, normalize(vec2(1.0, 1.7320508))), p.x);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * (0.3 + 0.7 * audioBass);
  float loopTime = mod(TIME * speed, 8.0) / 8.0;
  
  vec3 finalCol = vec3(0.0);
  float steps = gateCount;
  
  for(float i = 1.0; i <= 20.0; i += 1.0) {
    if (i > steps) break;
    float z = fract(i / steps - loopTime);
    float scale = exp(-z * 4.0) * (2.8 + beat * 0.4);
    float angle = z * tunnelTwist * 3.1415926;
    
    vec2 rotUV = vec2(
      uv.x * cos(angle) - uv.y * sin(angle),
      uv.x * sin(angle) + uv.y * cos(angle)
    );
    
    float d = abs(hexDist(rotUV) - scale);
    float beam = (0.012 / (d + 0.008)) * (1.0 - z);
    vec3 col = mix(primaryColor.rgb, accentColor.rgb, sin(i * 0.8 + loopTime * 6.2831853) * 0.5 + 0.5);
    finalCol += col * beam * laserBloom;
  }
  
  // V-fan festival lasers from center
  vec2 luv = abs(uv);
  float vLaser = 0.004 / (abs(luv.y - luv.x * laserSpread * 0.5) + 0.004);
  vLaser *= smoothstep(0.0, 0.4, length(uv));
  finalCol += accentColor.rgb * vLaser * (0.6 + beat * 0.8);
  
  finalCol = finalCol / (1.0 + finalCol * 0.4); // soft-clip
  gl_FragColor = vec4(clamp(finalCol, 0.0, 1.0), 1.0);
}
