/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glossy Pop Candy Hearts and Twinkling Bokeh Stars",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "popDensity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "heartSize", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.1, "MAX": 0.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.3, 0.6, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0)
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0) / 4.0;
  return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)),
                  dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tau = 6.2831853;
  float loopT = mod(TIME * speed, 8.0) / 8.0 * tau;
  float bounce = abs(sin(loopT * 2.0)) * 0.1 + audioBass * 0.15;
  
  vec3 col = mix(vec3(0.05, 0.02, 0.08), vec3(0.15, 0.05, 0.2), uv.y + 0.5);
  
  vec2 st = uv * popDensity;
  vec2 id = floor(st);
  vec2 p = fract(st) - 0.5;
  
  float n = sin(id.x * 12.9898 + id.y * 78.233);
  float tShift = loopT + n * tau;
  p += vec2(cos(tShift), sin(tShift)) * 0.2;
  
  vec2 hP = p / heartSize;
  hP.y -= bounce;
  float d = sdHeart(hP * 1.5);
  float heartShape = smoothstep(0.02, -0.02, d);
  
  vec3 heartCol = hsv2rgb(vec3(fract(hueShift + n * 0.3), 0.8, 1.0)) * primaryColor.rgb;
  vec3 spec = vec3(1.0) * smoothstep(0.1, 0.0, length(hP - vec2(-0.05, 0.1)));
  
  col += (heartCol + spec) * heartShape;
  
  float star = 0.01 / (abs(p.x * p.y) + 0.002) * step(length(p), 0.2);
  col += vec3(1.0, 0.9, 0.5) * star * (0.5 + 0.5 * sin(loopT * 4.0 + n * 6.0)) * glowIntensity;
  
  gl_FragColor = vec4(col, 1.0);
}
