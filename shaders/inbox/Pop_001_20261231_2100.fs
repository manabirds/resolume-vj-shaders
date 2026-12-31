/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Plump glossy cardioid hearts and 5-point candy stars sparkle with sharp specular highlights and vibrant festival energy.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "scale",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 0.5,
      "MAX": 5.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.1,
      "MAX": 1.5
    },
    {
      "NAME": "sparkleDensity",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 2.0,
      "MAX": 12.0
    }
  ]
}*/
vec3 rgb2hsv(vec3 c) {
    vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
    vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
    vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
    float d = q.x - min(q.w, q.y);
    float e = 1.0e-10;
    return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float cardioidSDF(vec2 p) {
    float r = length(p);
    float theta = atan(p.y, p.x);
    return r - (1.0 - sin(theta));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy, RENDERSIZE.xy);
    uv *= scale;
    
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    float beat = pow(0.5 + 0.5 * cos(t), 4.0);
    
    vec2 center = vec2(sin(t * 0.5) * 0.3, cos(t * 0.3) * 0.2);
    vec2 p = uv - center;
    
    float dCardioid = cardioidSDF(p * 2.0);
    float heartMask = smoothstep(0.1, 0.0, dCardioid);
    
    vec2 grid = fract(uv * sparkleDensity) - 0.5;
    float sparkle = max(0.0, 1.0 - length(grid) * 3.0);
    sparkle *= pow(0.5 + 0.5 * sin(t * 4.0 + dot(floor(uv * sparkleDensity), vec2(12.9898, 78.233))), 2.0);
    
    vec3 col = vec3(0.05, 0.02, 0.1);
    vec3 candyPink = vec3(1.0, 0.3, 0.6);
    vec3 candyCyan = vec3(0.1, 0.8, 1.0);
    vec3 candyYellow = vec3(1.0, 0.9, 0.2);
    
    col += candyPink * heartMask * (1.0 + beat * 0.5);
    col += candyCyan * sparkle * glowIntensity;
    
    // Add glossy specular highlight
    vec2 lightPos = p - vec2(-0.2, 0.3);
    float spec = smoothstep(0.3, 0.0, length(lightPos)) * heartMask;
    col += vec3(1.0) * spec * 0.8;
    
    // Hue shift adjustment
    vec3 hsv = rgb2hsv(col);
    hsv.x = fract(hsv.x + hueShift);
    col = hsv2rgb(hsv);
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
