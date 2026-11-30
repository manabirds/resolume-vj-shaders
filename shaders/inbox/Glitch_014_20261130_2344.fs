/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "glitchIntensity",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "waveFreq",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 1.0,
      "MAX": 15.0
    },
    {
      "NAME": "splitAmount",
      "TYPE": "float",
      "DEFAULT": 0.01,
      "MIN": 0.0,
      "MAX": 0.05
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.1,
      "MAX": 1.5
    }
  ]
}*/

vec3 mod289(vec3 x) { return x - floor(x * (1.0 / 289.0)) * 289.0; }
vec2 mod289(vec2 x) { return x - floor(x * (1.0 / 289.0)) * 289.0; }
vec3 permute(vec3 x) { return mod289(((x*34.0)+1.0)*x); }

float snoise(vec2 v) {
  const vec2 C = vec2(0.211324865405187, 0.366025403784439);
  vec2 i  = floor(v + dot(v, C.yy));
  vec2 x0 = v - i + dot(i, C.xx);
  vec2 i1;
  i1 = (x0.x > x0.y) ? vec2(1.0, 0.0) : vec2(0.0, 1.0);
  vec4 x12 = x0.xyxy + C.xxzz;
  x12.xy -= i1;
  i = mod289(i);
  vec3 p = permute(permute(i.y + vec3(0.0, i1.y, 1.0))
        + i.x + vec3(0.0, i1.x, 1.0));
  vec3 m = max(0.5 - vec3(dot(x0,x0), dot(x12.xy,x12.xy), dot(x12.zw,x12.zw)), 0.0);
  m = m*m;
  m = m*m;
  vec3 x = 2.0 * fract(p * C.xxx) - 1.0;
  vec3 h = abs(x) - 0.5;
  vec3 ox = floor(x + 0.5);
  vec3 a0 = x - ox;
  m *= 1.79284291400159 - 0.85373472095314 * (a0*a0 + h*h);
  vec3 g;
  g.x  = a0.x  * x0.x  + h.x  * x0.y;
  g.yz = a0.yz * x12.xz + h.yz * x12.yw;
  return 130.0 * dot(m, g);
}

vec3 hue2rgb(float hue) {
  vec3 rgb = clamp(abs(mod(hue * 6.0 + vec3(0.0, 4.0, 2.0), 6.0) - 3.0) - 1.0, 0.0, 1.0);
  return rgb * rgb * (3.0 - 2.0 * rgb);
}

void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 p = (gl_FragCoord.xy * 2.0 - RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  float t = TIME * speed * 0.5;
  
  float slice = floor(p.y * 20.0 + t * 5.0);
  float sliceNoise = snoise(vec2(slice, t));
  if (abs(sliceNoise) > 0.8) {
    p.x += (sliceNoise * 0.1) * glitchIntensity;
  }
  
  float wave = sin(p.y * waveFreq + t * 3.0 + snoise(p * 2.0 + t) * 2.0);
  p.x += wave * 0.05;
  
  vec2 uvR = uv + vec2(splitAmount, 0.0);
  vec2 uvG = uv;
  vec2 uvB = uv - vec2(splitAmount, 0.0);
  
  float patR = smoothstep(0.4, 0.6, abs(sin((uvR.x + t * 0.2) * 10.0 + snoise(uvR * 5.0 + t))));
  float patG = smoothstep(0.4, 0.6, abs(cos((uvG.y - t * 0.3) * 12.0 + snoise(uvG * 4.0 - t))));
  float patB = smoothstep(0.4, 0.6, abs(sin((uvB.x - uvB.y + t * 0.4) * 8.0)));
  
  float dataStream = step(0.7, fract(uv.x * 20.0 + t * 2.0)) * step(0.5, snoise(vec2(floor(uv.x * 20.0), floor(t * 5.0))));
  
  vec3 colR = hue2rgb(hueShift + 0.0) * patR * (1.0 + dataStream);
  vec3 colG = hue2rgb(hueShift + 0.33) * patG;
  vec3 colB = hue2rgb(hueShift + 0.66) * patB;
  
  vec3 finalCol = (colR + colG + colB) * glowIntensity;
  
  float bg = smoothstep(0.8, 0.2, length(p)) * 0.05;
  finalCol += vec3(bg);
  
  finalCol = finalCol / (1.0 + finalCol);
  
  gl_FragColor = vec4(finalCol, 1.0);
}