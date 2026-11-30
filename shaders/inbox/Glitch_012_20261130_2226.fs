/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "scanlineDensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.0 }, { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.5 } ] }*/

vec3 mod289(vec3 x) { return x - floor(x * (1.0 / 289.0)) * 289.0; }
vec2 mod289(vec2 x) { return x - floor(x * (1.0 / 289.0)) * 289.0; }
vec3 permute(vec3 x) { return mod289(((x*34.0)+1.0)*x); }

float snoise(vec2 v) {
  const vec2 C = vec2(0.211324865405187, 0.366025403784439);
  vec2 i  = floor(v + dot(v, C.yy));
  vec2 x0 = v - i + dot(i, C.xx);
  vec2 i1;
  i1 = (x0.x > x0.y) ? vec2(1.0, 0.0) : vec2(0.0, 1.0);
  vec2 x1 = x0.xy - i1 + C.xx;
  vec2 x2 = x0.xy - 2.0 * C.xx;
  i = mod289(i);
  vec3 p = permute(permute(i.y + vec3(0.0, i1.y, i.y )) + i.x + vec3(0.0, i1.x, i1.z ));
  vec3 m = max(0.5 - vec3(dot(x0,x0), dot(x1,x1), dot(x2,x2)), 0.0);
  m = m*m;
  m = m*m;
  vec3 x = 2.0 * fract(p * C.xxx) - 1.0;
  vec3 h = abs(x) - 0.5;
  vec3 ox = floor(x + 0.5);
  vec3 a0 = x - ox;
  m *= 1.79284291400159 - 0.85373472095314 * (a0*a0 + h*h);
  vec3 g;
  g.x  = a0.x  * x0.x  + h.x  * x0.y;
  g.yz = a0.yz * vec2(x1.x,x2.x) + h.yz * vec2(x1.y,x2.y);
  return 130.0 * dot(m, g);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  float t = TIME * speed;
  
  float noiseLine = snoise(vec2(t * 2.0, uv.y * 10.0));
  float glitchBlock = step(1.0 - (glitchAmount * 0.2), snoise(vec2(floor(t * 5.0), floor(uv.y * 20.0))));
  uv.x += glitchBlock * noiseLine * 0.05 * glitchAmount;
  
  vec2 center = uv - 0.5;
  float dist = length(center);
  
  float bar1 = smoothstep(0.4, 0.42, abs(center.x + sin(t + uv.y * 5.0) * 0.2));
  float bar2 = smoothstep(0.3, 0.31, abs(center.y + cos(t * 0.8) * 0.3));
  float pattern = (1.0 - bar1) * (1.0 - bar2);
  
  float scanline = sin(uv.y * RENDERSIZE.y * scanlineDensity * 0.5) * 0.15 + 0.85;
  
  float split = chromaSplit * 0.01;
  float rPattern = ((1.0 - smoothstep(0.4, 0.42, abs((center.x + split) + sin(t + uv.y * 5.0) * 0.2))) * (1.0 - smoothstep(0.3, 0.31, abs(center.y + cos(t * 0.8) * 0.3))));
  float bPattern = ((1.0 - smoothstep(0.4, 0.42, abs((center.x - split) + sin(t + uv.y * 5.0) * 0.2))) * (1.0 - smoothstep(0.3, 0.31, abs(center.y + cos(t * 0.8) * 0.3))));
  
  vec3 col = vec3(rPattern, pattern, bPattern);
  float hue = mod(hueShift + t * 0.05, 1.0);
  vec3 tintedCol = hsv2rgb(vec3(hue, 0.8, 1.0));
  
  col *= tintedCol * glowIntensity * scanline;
  col += vec3(glitchBlock * 0.5);
  
  float alpha = max(max(col.r, col.g), col.b);
  gl_FragColor = vec4(col, alpha);
}