/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "structureScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "gateOpen", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.2 },
    { "NAME": "metallicRough", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
float map(vec3 p, float t, float bass) {
  vec3 q = p;
  q.z = mod(q.z + t * 4.0, 4.0) - 2.0;
  float core = length(max(abs(q.xy) - vec2(gateOpen + bass * 0.2), 0.0)) - 0.25;
  float column = min(abs(q.x) - 0.8, abs(q.y) - 0.8);
  float pillars = max(column, -length(q.xy) + 1.1);
  float notches = sin(q.x * structureScale) * sin(q.y * structureScale) * 0.08;
  return min(core, pillars) + notches;
}

vec3 getNormal(vec3 p, float t, float bass) {
  vec2 e = vec2(0.003, 0.0);
  return normalize(vec3(
    map(p + e.xyy, t, bass) - map(p - e.xyy, t, bass),
    map(p + e.yxy, t, bass) - map(p - e.yxy, t, bass),
    map(p + e.yyx, t, bass) - map(p - e.yyx, t, bass)
  ));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float bass = pow(clamp(audioBass, 0.0, 1.0), 2.0);

  vec3 ro = vec3(0.0, 0.0, -3.0);
  vec3 rd = normalize(vec3(uv, 1.1));
  float d = 0.0;
  float dist = 0.0;
  for(int i = 0; i < 38; i++) {
    vec3 p = ro + rd * dist;
    d = map(p, t, bass);
    if (d < 0.002 || dist > 18.0) break;
    dist += d;
  }

  vec3 col = vec3(0.02, 0.02, 0.03);
  if (dist < 18.0) {
    vec3 p = ro + rd * dist;
    vec3 n = getNormal(p, t, bass);
    vec3 lightPos = vec3(sin(t) * 1.5, cos(t) * 1.5, ro.z + dist - 0.5);
    vec3 ld = normalize(lightPos - p);
    float diff = max(dot(n, ld), 0.0);
    float spec = pow(max(dot(reflect(-ld, n), -rd), 0.0), 16.0 * metallicRough);
    float ao = clamp(d * 10.0, 0.0, 1.0);
    col = vec3(0.12, 0.14, 0.17) * diff * ao + vec3(0.8) * spec * 0.7;

    float laser = exp(-abs(p.x) * 14.0) + exp(-abs(p.y) * 14.0);
    vec3 laserCol = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.1, 0.2), mod(hueShift + 0.3, 1.0));
    col += laserCol * laser * laserIntensity * (0.8 + bass * 0.6);
  }
  col *= exp(-dist * 0.08);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
