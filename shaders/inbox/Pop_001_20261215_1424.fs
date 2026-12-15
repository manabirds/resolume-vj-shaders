/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "shapeSize", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "glossIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "bokehDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "pulseAmount", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "starMix", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float dot2(in vec2 v) { return dot(v,v); }

float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0)
    return sqrt(dot2(p - vec2(0.25, 0.75))) - sqrt(2.0)/4.0;
  return sqrt(min(dot2(p - vec2(0.00, 1.00)), dot2(p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar5(in vec2 p, in float r, in float rf) {
  const vec2 k1 = vec2(0.809016994375, -0.587785252292);
  const vec2 k2 = vec2(-k1.x, k1.y);
  p.x = abs(p.x);
  p -= 2.0 * max(dot(k1, p), 0.0) * k1;
  p -= 2.0 * max(dot(k2, p), 0.0) * k2;
  p.x = abs(p.x);
  p.y -= r;
  vec2 ba = rf * vec2(-sin(0.6283185), cos(0.6283185)) - vec2(0.0, -r);
  float h = clamp(dot(p, ba) / dot(ba, ba), 0.0, 1.0);
  return length(p - ba * h) * sign(p.y * ba.x - p.x * ba.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  float bounce = sin(t * 2.0) * 0.08 + beat * pulseAmount * 0.08;
  
  vec3 col = vec3(0.02, 0.01, 0.04);
  
  // Background bokeh bubbles
  for (int i = 0; i < 7; i++) {
    float fi = float(i);
    float a = fi * 0.897 + t * (0.5 + fi * 0.1);
    vec2 bPos = vec2(sin(a * 1.3), cos(a)) * (0.35 + fi * 0.08);
    float bDist = length(uv - bPos);
    float bRad = (0.08 + 0.04 * sin(t + fi)) * bokehDensity;
    vec3 bCol = hsv2rgb(vec3(fract(fi * 0.15 + hueShift + t * 0.1), 0.65, 0.85));
    col += bCol * smoothstep(bRad, 0.0, bDist) * 0.22;
  }
  
  // Central Candy / Star Object
  vec2 p = uv - vec2(0.0, bounce);
  float rot = sin(t) * 0.25;
  mat2 m = mat2(cos(rot), -sin(rot), sin(rot), cos(rot));
  p = m * p;
  
  float curScale = shapeSize * (1.0 + beat * 0.15 * pulseAmount);
  vec2 pHeart = (p + vec2(0.0, 0.08)) / (curScale * 1.5);
  float dH = sdHeart(vec2(pHeart.x, -pHeart.y + 0.35)) * (curScale * 1.5);
  float dS = sdStar5(p, curScale * 1.1, 0.45);
  float d = mix(dH, dS, starMix);
  
  if (d < 0.0) {
    float depth = sqrt(max(0.0, 1.0 - pow(d / -curScale, 2.0)));
    vec2 grad = vec2(dFdx(d), dFdy(d));
    vec3 n = normalize(vec3(-grad * 15.0, depth));
    vec3 lp = normalize(vec3(cos(t * 1.5) * 0.6, 0.7, 1.0));
    float diff = max(dot(n, lp), 0.0);
    vec3 ref = reflect(-lp, n);
    float spec = pow(max(ref.z, 0.0), 28.0) * glossIntensity;
    float rim = pow(1.0 - max(dot(n, vec3(0.0, 0.0, 1.0)), 0.0), 2.5);
    
    vec3 baseCol = hsv2rgb(vec3(fract(0.92 + hueShift + sin(t)*0.1), 0.85, 0.95));
    col = baseCol * (0.4 + 0.6 * diff) + vec3(1.0) * spec + vec3(1.0, 0.8, 0.9) * rim * 0.8;
  } else {
    col += hsv2rgb(vec3(fract(0.92 + hueShift), 0.8, 1.0)) * exp(-max(d, 0.0) * 8.0) * 0.75;
  }
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
