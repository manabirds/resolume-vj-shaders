/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer4 / Main Visual] A complex folding fractal interior engulfs the camera view with recursive metallic structures and glowing orbit traps.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.35,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.35,
      "MIN": 1.6,
      "MAX": 3.1
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.75,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uAudioGain",
      "TYPE": "float",
      "DEFAULT": 0.65,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uOrbitTint",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void boxFold(inout vec3 z, inout float dz) {
  z = clamp(z, -1.0, 1.0) * 2.0 - z;
}

void sphereFold(inout vec3 z, inout float dz) {
  float r2 = dot(z, z);
  float minRadius2 = 0.5;
  float fixedRadius2 = 1.0;
  if (r2 < minRadius2) {
    float temp = (fixedRadius2 / minRadius2);
    z *= temp;
    dz *= temp;
  } else if (r2 < fixedRadius2) {
    float temp = (fixedRadius2 / r2);
    z *= temp;
    dz *= temp;
  }
}

float map(vec3 z, out float minR) {
  vec3 offset = z;
  float dr = 1.0;
  minR = 10.0;
  for (int n = 0; n < 5; n++) {
    boxFold(z, dr);
    sphereFold(z, dr);
    z = z * 2.0 + offset;
    dr = dr * 2.0 + 1.0;
    minR = min(minR, length(z));
  }
  return (length(z) - 1.5) / abs(dr);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  vec2 tCircle = vec2(cos(t), sin(t));

  vec3 ro = vec3(tCircle.x * 0.5, 0.0, tCircle.y * 0.5 - 2.0);
  vec3 rd = normalize(vec3(uv, 1.0));

  float totalDist = 0.0;
  float minR = 10.0;
  int steps = 0;
  for (int i = 0; i < 42; i++) {
    vec3 p = ro + rd * totalDist;
    float d = map(p, minR);
    if (d < 0.001 || totalDist > 10.0) break;
    totalDist += d * 0.72;
    steps++;
  }

  vec3 col = vec3(0.0);
  if (totalDist < 10.0) {
    vec3 ambient = vec3(0.05, 0.1, 0.2);
    vec3 orbitColor = 0.5 + 0.5 * cos(minR * 3.0 + vec3(0.0, 2.09, 4.18) + uOrbitTint);
    col = ambient + orbitColor * (float(steps) / 42.0) * uGlow;
  }

  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}
