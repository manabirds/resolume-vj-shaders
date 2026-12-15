/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "heartBounce", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "candyGloss", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "starDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.25, 0.65, 1.0] }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0) / 4.0;
  }
  return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar5(vec2 p, float r, float rf) {
  const vec2 k1 = vec2(0.809016994, -0.587785252);
  const vec2 k2 = vec2(-k1.x, k1.y);
  p.x = abs(p.x);
  p -= 2.0 * max(dot(k1, p), 0.0) * k1;
  p -= 2.0 * max(dot(k2, p), 0.0) * k2;
  p.x = abs(p.x);
  p.y -= r;
  vec2 ba = rf * vec2(-k1.y, k1.x) - vec2(0.0, 1.0);
  float h = clamp(dot(p, ba) / dot(ba, ba), 0.0, r);
  return length(p - ba * h) * sign(p.y * ba.x - p.x * ba.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.25 + audioBass * 0.3;

  // Heart center pulsing with bounce
  vec2 heartUV = uv * (2.8 - beat * heartBounce) + vec2(0.0, 0.35);
  float dHeart = sdHeart(heartUV);

  // Candy 2.5D normal & specular lighting
  vec2 eps = vec2(0.005, 0.0);
  vec3 N = normalize(vec3(sdHeart(heartUV + eps.xy) - dHeart, sdHeart(heartUV + eps.yx) - dHeart, 0.08));
  vec3 L = normalize(vec3(cos(t) * 0.7, sin(t) * 0.7 + 0.3, 0.8));
  vec3 V = vec3(0.0, 0.0, 1.0);
  float NdotL = max(dot(N, L), 0.0);
  float spec = pow(max(dot(reflect(-L, N), V), 0.0), 28.0) * candyGloss;
  float rim = pow(1.0 - max(dot(N, V), 0.0), 3.0) * 0.6;

  // Plump Candy Heart fill
  vec3 heartColor = primaryColor.rgb;
  heartColor = mix(heartColor, vec3(1.0, 0.85, 0.95), rim);
  heartColor += vec3(spec);
  float heartMask = smoothstep(0.02, -0.02, dHeart);

  // Twinkling stars & bokeh bubbles background
  vec2 starUV = fract((uv + vec2(cos(t * 0.5), sin(t * 0.5)) * 0.2) * 3.5 * starDensity) - 0.5;
  float dStar = sdStar5(starUV, 0.12, 0.45);
  float starMask = smoothstep(0.015, -0.015, dStar);

  // Diamond sparkles
  float sparkle = pow(max(1.0 - length(starUV * vec2(8.0, 1.0)), 0.0) + max(1.0 - length(starUV * vec2(1.0, 8.0)), 0.0), 3.0);

  vec3 bgCol = mix(vec3(0.1, 0.02, 0.18), vec3(0.3, 0.05, 0.35), length(uv));
  vec3 starCol = vec3(1.0, 0.92, 0.45) * (starMask + sparkle * 0.7);

  vec3 col = bgCol + starCol * (0.8 + 0.4 * sin(t * 2.0));
  col = mix(col, heartColor, heartMask);

  col = col / (1.0 + col * 0.2);
  gl_FragColor = vec4(col, 1.0);
}
