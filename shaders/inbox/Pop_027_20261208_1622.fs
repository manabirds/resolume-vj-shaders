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
      "NAME": "scaleSize",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.5,
      "MAX": 2.5
    },
    {
      "NAME": "density",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 2.0,
      "MAX": 10.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 1.5
    },
    {
      "NAME": "primaryColor",
      "TYPE": "color",
      "DEFAULT": [1.0, 0.2, 0.6, 1.0]
    }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHeart(vec2 p) {
  p.y -= 0.2;
  float x = abs(p.x);
  float y = p.y;
  if (y + x > 1.0)
    return sqrt(dot(p - vec2(0.5, 0.5), p - vec2(0.5, 0.5))) - 0.0;
  return sqrt(min(dot(p - vec2(-0.25, 0.25), p - vec2(-0.25, 0.25)),
                  dot(p - vec2(0.25, 0.25), p - vec2(0.25, 0.25)))) -
         max(x + y, 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= scaleSize;
  
  float t = TIME * speed + phase * 6.2831853;
  
  vec3 col = vec3(0.02, 0.01, 0.05);
  
  vec2 gv = fract(uv * density) - 0.5;
  vec2 id = floor(uv * density);
  
  float n = fract(sin(dot(id, vec2(12.9898, 78.233))) * 43758.5453);
  
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
  float audioBoost = 1.0 + audioBass * 0.8;
  
  float d = 1.0;
  vec3 shapeCol = primaryColor.rgb;
  
  if (n < 0.33) {
    d = sdHeart(gv * 2.0);
    shapeCol = mix(primaryColor.rgb, vec3(1.0, 0.4, 0.8), n * 3.0);
  } else if (n < 0.66) {
    float a = t + n * 6.28;
    vec2 st = gv;
    float r = length(st);
    d = r - (0.2 + 0.05 * sin(a * 4.0));
    shapeCol = vec3(0.2, 0.9, 1.0);
  } else {
    vec2 st = gv;
    float r = length(st);
    d = r - 0.15 * (1.0 + 0.2 * beat * audioBoost);
    shapeCol = vec3(1.0, 0.9, 0.2);
  }
  
  float mask = smoothstep(0.02, 0.0, d);
  float specular = smoothstep(0.05, 0.0, d - 0.02);
  
  vec3 finalColor = shapeCol * mask * (1.0 + specular * 1.5);
  finalColor *= glowIntensity * audioBoost;
  
  // Rainbow wave bg
  float wave = sin(uv.x * 4.0 + t) * cos(uv.y * 4.0 - t);
  vec3 waveCol = hsv2rgb(vec3(hueShift + wave * 0.2 + t * 0.05, 0.8, 0.3));
  
  col += waveCol * 0.4 + finalColor;
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}