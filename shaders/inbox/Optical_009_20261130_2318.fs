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
      "NAME": "scale",
      "TYPE": "float",
      "DEFAULT": 10.0,
      "MIN": 2.0,
      "MAX": 30.0
    },
    {
      "NAME": "rotation",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": -2.0,
      "MAX": 2.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 1.5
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

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed * 0.2;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float rot1 = a + t * rotation;
    float rot2 = a - t * rotation * 0.8;
    
    float pattern1 = sin(r * scale + rot1 * 6.0);
    float pattern2 = cos(r * scale * 1.2 - rot2 * 6.0);
    
    float interference = abs(pattern1 * pattern2);
    interference = pow(interference, 2.0);
    
    float centerMask = smoothstep(0.8, 0.1, r);
    float finalVal = interference * centerMask * glowIntensity;
    
    vec3 baseColor = vec3(0.1, 0.6, 1.0);
    vec3 hsv = rgb2hsv(baseColor);
    hsv.x = fract(hsv.x + hueShift + r * 0.2);
    vec3 col = hsv2rgb(hsv) * finalVal;
    
    float alpha = dot(col, vec3(0.299, 0.587, 0.114));
    gl_FragColor = vec4(col, alpha);
}