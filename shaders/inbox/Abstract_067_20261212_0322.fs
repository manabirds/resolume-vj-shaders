/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "warpComplexity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "colorContrast", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "color1", "TYPE": "color", "DEFAULT": [0.1, 0.0, 0.8, 1.0] },
    { "NAME": "color2", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.4, 1.0] }
  ]
}*/
vec3 palette( in float t, in vec3 a, in vec3 b, in vec3 c, in vec3 d ) {
    return a + b*cos( 6.28318*(c*t+d) );
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tau = 6.2831853;
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * tau;
  
  vec2 tCircle = vec2(cos(t), sin(t));
  vec2 p = uv * warpComplexity;
  
  for (int i = 1; i < 4; i++) {
    float fi = float(i);
    p.x += sin(p.y * fi + tCircle.x + audioBass * 0.3) / fi;
    p.y += cos(p.x * fi + tCircle.y + audioHigh * 0.3) / fi;
  }
  
  float len = length(p);
  float v = sin(p.x * 2.0 + p.y * 2.0 + tCircle.x);
  v += cos(len * 3.0 - tCircle.y);
  v = v * 0.5 + 0.5;
  
  vec3 baseCol = mix(color1.rgb, color2.rgb, sin(v * 3.14159 + hueShift * tau) * 0.5 + 0.5);
  vec3 pCol = palette(v + hueShift, vec3(0.5, 0.5, 0.5), vec3(0.5, 0.5, 0.5), vec3(1.0, 1.0, 1.0), vec3(0.0, 0.33, 0.67));
  
  vec3 finalColor = mix(baseCol, pCol, 0.6) * colorContrast;
  finalColor += pow(v, 4.0) * glowIntensity;
  
  gl_FragColor = vec4(clamp(finalColor, 0.0, 1.0), 1.0);
}
