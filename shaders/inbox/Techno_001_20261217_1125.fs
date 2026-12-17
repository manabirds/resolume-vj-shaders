/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uGateOpen", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uSpecular", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uBevel", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.02, "MAX": 0.2 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.15, 0.1, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float sdBox(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBass;

  float openOffset = (sin(tLoop) * 0.5 + 0.5) * uGateOpen * 0.45 + beat * 0.05;
  vec2 leftGateUV = uv - vec2(-0.55 - openOffset, 0.0);
  vec2 rightGateUV = uv - vec2(0.55 + openOffset, 0.0);

  float dL = sdBox(leftGateUV, vec2(0.5, 0.7));
  float dR = sdBox(rightGateUV, vec2(0.5, 0.7));
  float d = min(dL, dR);

  vec3 bg = vec3(0.02, 0.02, 0.03) + primaryColor.rgb * exp(-length(uv) * 4.0) * 0.8;

  vec3 col = bg;
  if (d < 0.0) {
    vec2 eps = vec2(0.005, 0.0);
    float ddx = min(sdBox(leftGateUV + eps.xy, vec2(0.5, 0.7)), sdBox(rightGateUV + eps.xy, vec2(0.5, 0.7))) - d;
    float ddy = min(sdBox(leftGateUV + eps.yx, vec2(0.5, 0.7)), sdBox(rightGateUV + eps.yx, vec2(0.5, 0.7))) - d;
    vec3 n = normalize(vec3(ddx, ddy, uBevel));

    vec3 lightPos = vec3(cos(tLoop) * 0.8, sin(tLoop) * 0.8, 0.6);
    vec3 lightDir = normalize(lightPos - vec3(uv, 0.0));
    float diff = max(dot(n, lightDir), 0.15);
    float spec = pow(max(dot(reflect(-lightDir, n), vec3(0.0, 0.0, 1.0)), 0.0), 32.0) * uSpecular;

    float brushed = fract(sin(dot(floor(uv * 120.0), vec2(12.9898, 78.233))) * 43758.54) * 0.08;
    vec3 metal = vec3(0.2, 0.22, 0.25) + brushed;
    col = metal * diff + vec3(spec);
  }

  float rim = smoothstep(0.02, 0.0, abs(d));
  col += primaryColor.rgb * rim * 2.0 * (1.0 + beat);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
