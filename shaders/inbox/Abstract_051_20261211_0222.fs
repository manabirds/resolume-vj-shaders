/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.2,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "scale",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.5,
      "MAX": 3.0
    },
    {
      "NAME": "complexity",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.2,
      "MAX": 1.5
    }
  ]
}*/
vec3 palette(float t) {
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.0, 0.33, 0.67);
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= scale;
  
  float t = mod(TIME * speed, 8.0) / 8.0;
  float angle = t * 6.2831853;
  
  // Seamless circular time mapping for noise/domain warp
  vec2 tCircle = vec2(cos(angle), sin(angle));
  
  vec2 p = uv;
  float r = length(p);
  float a = atan(p.y, p.x);
  
  vec2 uv2 = uv;
  float audioMod = 1.0 + audioMed * 0.5 + audioBass * 0.3;
  
  vec3 finalColor = vec3(0.0);
  
  for (float i = 1.0; i < 4.0; i++) {
    uv2.x += sin(uv2.y + tCircle.x + i * 1.5) / complexity * audioMod;
    uv2.y += cos(uv2.x + tCircle.y + i * 1.5) / complexity;
    
    float dist = length(uv2);
    
    vec3 col = palette(dist * 0.8 + hueShift + t + i * 0.3);
    
    // Sharp luminous energy rings
    float f = sin(dist * (complexity + i * 2.0) - angle * 4.0);
    f = abs(f);
    f = pow(0.05 / f, 1.2);
    
    finalColor += col * f;
  }
  
  // Add central plasma swirl
  float swirl = sin(a * 5.0 + angle * 2.0 + r * 10.0);
  finalColor += vec3(0.1, 0.5, 0.9) * abs(swirl) / (r + 0.2) * glowIntensity;
  
  finalColor = clamp(finalColor * glowIntensity, 0.0, 1.0);
  gl_FragColor = vec4(finalColor, 1.0);
}
